mergeInto(LibraryManager.library, {

	/**
	* クエリパラメータ全体取得
	*/
	web_GetParam : function () {
	
		//console.log("location.search:"+location.search);
		
		var returnStr = location.search;
		var bufferSize = lengthBytesUTF8(returnStr) + 1;
		var buffer = _malloc(bufferSize);
		stringToUTF8(returnStr, buffer, bufferSize);
		return buffer;
		
		return location.search;
	},
	
	/**
	* ブラウザリロード
	*/
	web_browser_reload : function () {
		window.parent.postMessage("web_browser_reload", "*");
		
	},
	
	
	/**
	* ダイヤ購入ウィンドウ表示
	*/
	web_show_purchase : function () {
		window.parent.postMessage("web_show_purchase", "*");
		
	},
	
	
	/**
	* 名前送信
	*/
	web_setUserName : function (uid , zstr) {
		//console.log("web_setUserName:uid " + Pointer_stringify(uid));
		//console.log("web_setUserName:str " + Pointer_stringify(str));
		window.parent.postMessage("web_setUserName@" + Pointer_stringify(uid) + "@" + Pointer_stringify(str), "*" );
	},
	
	/**
	* コメント送信
	*/
	web_setAppeal : function (uid , str) {
		//console.log("web_setAppeal:uid " + Pointer_stringify(uid));
		//console.log("web_setAppeal:str " + Pointer_stringify(str));
		window.parent.postMessage("web_setAppeal@" + Pointer_stringify(uid) + "@" + Pointer_stringify(str), "*" );
	},

	/**
	* テキスト送信汎用型
	*/
	web_setText : function (uid , str , type) {
		window.parent.postMessage("web_setInspection@" + Pointer_stringify(uid) + "@" + Pointer_stringify(str) + "@" + Pointer_stringify(type), "*" );
	},

	/**
	* ウィンドウ
	*/
	OpenWindowSet : function(urlPtr)
	{
	        //引数の定義
	        var url = Pointer_stringify(urlPtr);
		
		window.parent.postMessage("OpenWindowSet@" + url, "*" );
		window.postMessage("OpenWindowSet@" + url, "*" );
	},
	/**
	* ウィンドウ
	*/
	OpenWindow : function(urlPtr)
	{
	        //引数の定義
	        var url = Pointer_stringify(urlPtr);
		
		window.parent.postMessage("OpenWindow@" + url, "*" );
		window.postMessage("OpenWindow@" + url, "*" );
	},
	
	/**
	* 課金
	*/
	web_purchase_command : function (id) {
		window.parent.postMessage("purchase_command@" + Pointer_stringify(id), "*" );
	},

});